using System;

public class Test
{
    private int Mid;
    private int Final;
    // 物件屬性
    public int MyMid
    {
        get
        {
            return Mid;
        }
        set
        {
            if (value < 0 || value > 100)
                Mid = 0;
            else Mid = value;
        }
    }
    public int MyFinal
    {
        get
        {
            return Final;
        }
        set
        {
            if (value < 0 || value > 100)
                Final = 0;
            else Final = value;
        }
    }
}
