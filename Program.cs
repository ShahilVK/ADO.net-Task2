using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static string conString = "Server=LAPTOP-7K5MS1L7\\SQLEXPRESS;Database=SchoolDB;Integrated Security=True;";

    static void Main()
    {
        using (SqlConnection con = new SqlConnection(conString))
        {
            // 1️⃣ CREATE DATA ADAPTER
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);

            // Auto-generate Insert/Update/Delete Commands
            SqlCommandBuilder cb = new SqlCommandBuilder(da);

            // 2️⃣ POPULATE DATASET
            DataSet ds = new DataSet();
            da.Fill(ds, "Students");

            Console.WriteLine("Original Data:");
            Display(ds.Tables["Students"]);

            // 3️⃣ MODIFY DATA IN DATASET (Change age of first student)
            DataRow row = ds.Tables["Students"].Rows[0];
            row["Age"] = 25;       // Modify age
            Console.WriteLine("\nAge Updated in DataSet!");

            // 4️⃣ UPDATE CHANGES BACK TO DATABASE
            da.Update(ds, "Students");
            Console.WriteLine("Changes Updated to Database Successfully!");

            // 5️⃣ FILTER DATA USING DATAVIEW (Age >= 20)
            DataView dv = new DataView(ds.Tables["Students"]);
            dv.RowFilter = "Age >= 20";

            Console.WriteLine("\nFiltered Data (Age >= 20):");
            foreach (DataRowView r in dv)
            {
                Console.WriteLine(r["StudentID"] + " | " + r["FirstName"] + " | " + r["Age"]);
            }
        }
    }

    static void Display(DataTable dt)
    {
        foreach (DataRow row in dt.Rows)
        {
            Console.WriteLine(row["StudentID"] + " | " + row["FirstName"] + " | " + row["LastName"] + " | Age: " + row["Age"]);
        }
    }
}
