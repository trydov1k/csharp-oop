namespace Generics.Tables;

public class Table<TRow, TColumn, TValue>
{
    private readonly HashSet<TColumn> _columns;
    private readonly HashSet<TRow> _rows;
    private readonly Dictionary<(TRow, TColumn), TValue> _table;
    public readonly ExistedIndexer Existed;
    public readonly OpenIndexer Open;

    public Table()
    {
        _table = new Dictionary<(TRow, TColumn), TValue>();
        _rows = [];
        _columns = [];
        Open = new OpenIndexer(_table, _rows, _columns);
        Existed = new ExistedIndexer(_table, _rows, _columns);

        Rows = _rows;
        Columns = _columns;
    }

    public IReadOnlySet<TRow> Rows { get; }
    public IReadOnlySet<TColumn> Columns { get; }

    public void AddRow(TRow row)
    {
        _rows.Add(row);
    }

    public void AddColumn(TColumn column)
    {
        _columns.Add(column);
    }

    public class OpenIndexer(Dictionary<(TRow, TColumn), TValue> table, HashSet<TRow> rows, HashSet<TColumn> columns)
    {
        public TValue this[TRow row, TColumn column]
        {
            get =>
                table.TryGetValue((row, column), out var value)
                    ? value
                    : default;
            set
            {
                table[(row, column)] = value;
                rows.Add(row);
                columns.Add(column);
            }
        }
    }

    public class ExistedIndexer(Dictionary<(TRow, TColumn), TValue> table, HashSet<TRow> rows, HashSet<TColumn> columns)
    {
        public TValue this[TRow row, TColumn column]
        {
            get
            {
                EnsureRowAndColumnExist(row, column);
                return table.TryGetValue((row, column), out var value)
                    ? value
                    : default;
            }
            set
            {
                EnsureRowAndColumnExist(row, column);
                table[(row, column)] = value;
                rows.Add(row);
                columns.Add(column);
            }
        }

        private void EnsureRowAndColumnExist(TRow row, TColumn column)
        {
            if (!ContainsCell(row, column))
                throw new ArgumentException();
        }

        private bool ContainsCell(TRow row, TColumn column)
        {
            return rows.Contains(row) && columns.Contains(column);
        }
    }
}