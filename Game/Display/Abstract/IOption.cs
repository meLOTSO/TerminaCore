using Game.Display.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.Pipeline;
using TerminaCore.Graphics;

public interface IOption<T>
{
    public IReadOnlyList<ISelect<T>> Selects { get; }

    public event Action<ISelect<T>>? OnSelectAdd;
    public event Action<ISelect<T>>? OnSelectRemove;

    public void AddSelect(ISelect<T> select);
    public void RemoveSelect(ISelect<T> select);

    public IEnumerable<ISelect<T>> GetSelectedSelects();
}