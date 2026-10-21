namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;

public interface IPrototype<out T> where T : IPrototype<T>
{
    T Copy();
}