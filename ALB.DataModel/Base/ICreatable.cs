namespace ALB.DataModel.Base;

public interface ICreatable<out T> where T : class
{
    static abstract T Create();
}

