public class TypeCheck{
    public enum STATUS{
        TYPE,
        NOT_TYPE
    }
    public static STATUS IsType<T>(Type t){
        if(t == typeof(T)) return STATUS.TYPE;
        return STATUS.NOT_TYPE;
    }
}

public interface IPrint{
    string GetPrintStr();
};

public class Type1 : IPrint{
    public string GetPrintStr(){return "Type1";}
}
public class Type2 : IPrint{
    public string GetPrintStr(){return "Type2";}
}

class Program{
    public static void Main(string[] args){
        Type1 t0 = new();
        Type1? t1 = new();
        Type2 t2 = new();
        Console.WriteLine(t1!.GetPrintStr());
        Console.WriteLine(t2.GetPrintStr());
        Console.WriteLine(TypeCheck.IsType<Type1>(t1.GetType()));
        Console.WriteLine(TypeCheck.IsType<Type2>(t1.GetType()));
    }
}
