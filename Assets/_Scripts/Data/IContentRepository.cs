using System.Collections.Generic;

public interface IContentRepository<T> where T : ContentDefinitionSO
{
    IReadOnlyList<T> All { get; }
    bool TryGet(string id, out T item);
    T Get(string id);
}