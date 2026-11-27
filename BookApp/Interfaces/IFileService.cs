namespace BookApp.Interfaces;

public interface IFileService<T>
{
    List<T> Load();
    void Save(List<T> items);
    void Delete();
}
