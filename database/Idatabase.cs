namespace Projet1.database;
using System.Collections.Generic;

public interface Idatabase<T>
{
    void Insert(T objet);
    List<T> Select();
    void AddElementToList(double n,T objet);
    
}

