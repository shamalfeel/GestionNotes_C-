namespace Projet1.factory;


using Projet1.database;

enum TypeStockage
{
    MEMORY,
    BD
}
class DatabaseFactory
{
    private static TypeStockage type= TypeStockage.MEMORY;
    public static DatabaseMemory CreateDatabase()
    {
        switch (type)
        {
            case TypeStockage.MEMORY:
                return DatabaseMemory.GetInstance();
            break;
            default:
                throw new ArgumentNullException();
        }
    }

}