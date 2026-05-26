using System;


public interface IName :IData ,IGroup
{
    public string GetName();
    
}

public interface IData
{
    public string GetData();
    
}
public interface IGroup
{
    public string GetGroup();

}
/*
public interface INumber
{
    public string GetNumber();
}
*/
public class Person : IName
{
    public string GetName()
    {
        return "Person";
    }
    public string GetData()
    {
        return "Data";
    }
    public string GetGroup()
    {
        return "Group";
    }
}

public class Student : IData
{
    public string GetName()
    {
        return "Person";
    }
    public string GetData()
    {
        return "Data";
    }
    public string GetGroup()
    {
        return "Group";
    }

}







