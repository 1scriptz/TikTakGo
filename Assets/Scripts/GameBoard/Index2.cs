
/// <summary>
/// A simple class holding a row and column index
/// </summary>
public class Index2  {

    public int rowIndex = -1;
    public int columnIndex = -1;

    public Index2()
    {
        
    }
    public Index2(int rowIndex, int columnIndex)
    {
        this.rowIndex = rowIndex;
        this.columnIndex = columnIndex;


    }

    public void Set(int rowIndex, int colIndex)
    {
        this.rowIndex = rowIndex;
        this.columnIndex = colIndex;
    }
	
}
