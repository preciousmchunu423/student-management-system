// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Interface that defines the contract for database initialization and seeding

using ASPNETCore_DB.Data;

namespace ASPNETCore_DB.Interfaces
{
    public interface IDBInitializer
    {
        //Name : void Initialize(SQLiteDBContext context)
        //Purpose : Seeds the database with initial student data
        //Re-use : None
        //Method Parameters : SQLiteDBContext context - the database context to seed
        //Output Type : None
        void Initialize(SQLiteDBContext context);
    } // end interface
} // end namespace