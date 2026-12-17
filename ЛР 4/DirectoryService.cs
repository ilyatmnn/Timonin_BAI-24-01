using System.Collections.ObjectModel;
using System.Collections.Specialized;
namespace TaskTracker;
public interface IDirectoryService
{
    event NotifyCollectionChangedEventHandler? Changed;
    TaskItem[] Snapshot();
    void Save(TaskItem contact);
    void Delete(int id);
}
public sealed class DirectoryService : IDirectoryService
{
    private readonly ObservableCollection<TaskItem> contacts = new();
    private readonly object gate = new();
    private int nextId;
    public event NotifyCollectionChangedEventHandler? Changed;
    public DirectoryService() => contacts.CollectionChanged += (sender, args) => Changed?.Invoke(sender, args);
    public TaskItem[] Snapshot()
    {
        lock (gate) return contacts.Select(contact => contact with { }).ToArray();
    }
    public void Save(TaskItem contact)
    {
        lock (gate)
        {
            if (contact.Id == 0) contacts.Add(contact with { Id = ++nextId });
            else
            {
                var old = contacts.FirstOrDefault(item => item.Id == contact.Id);
                if (old is not null) contacts[contacts.IndexOf(old)] = contact with { };
            }
        }
    }
    public void Delete(int id)
    {
        lock (gate)
        {
            var old = contacts.FirstOrDefault(item => item.Id == id);
            if (old is not null) contacts.Remove(old);
        }
    }
}
