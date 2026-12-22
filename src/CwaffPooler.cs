namespace CwaffingTheGungy;

/// <summary>Helper class for handling the automatic pooling of various GameObjects and Components</summary>
public class CwaffPooler<T> // : ICollection<T>, IEnumerable<T>, IEnumerable
{
  private Func<T> _createFunc; // called whenever a new T must be created

  private Action<T> _returnFunc; // called whenever an old T is returned to a pool

  private Action<T> _resetFunc; // called whenever an old T must be drawn from a pool

  private LinkedList<T> _pool = new();

  private LinkedList<T> _inUse = new();

  private CwaffPooler() {} // private constructor

  public static CwaffPooler<T> Create(Func<T> createFunc, Action<T> returnFunc, Action<T> resetFunc)
  {
    CwaffPooler<T> pooler = new();
    pooler._createFunc = createFunc;
    pooler._returnFunc = returnFunc;
    pooler._resetFunc = resetFunc;
    CwaffEvents.OnFloorEnded += pooler.OnFloorEnded;
    return pooler;
  }

  private void OnFloorEnded()
  {
    this._pool.Clear();
    this._inUse.Clear();
  }

  public T Rent()
  {
    if (this._pool.Count == 0)
      this._pool.AddLast(this._createFunc());

    LinkedListNode<T> node = this._pool.Last;
    this._pool.RemoveLast();

    T item = node.Value;
    this._resetFunc(item);

    node.Value = default;
    this._inUse.AddLast(node);
    // Lazy.DebugConsoleLog($"rented: active {this._inUse.Count}, inactive {this._pool.Count}");

    return item;
  }

  public void Return(T item)
  {
    LinkedListNode<T> node = this._inUse.Last;
    this._inUse.RemoveLast();
    node.Value = item;
    this._pool.AddLast(node);
    this._returnFunc(item);
    // Lazy.DebugConsoleLog($"returned: active {this._inUse.Count}, inactive {this._pool.Count}");
  }
}
