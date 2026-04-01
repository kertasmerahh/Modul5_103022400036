// See https://aka.ms/new-console-template for more information

public class PemrosesanData
{
    public void DapatkanNilaiTerbesar<T>(T item1, T item2, T item3)
    {
        dynamic a = item1;
        dynamic b = item2;
        dynamic c = item3;

        if (a > b && b > c)
        {
            Console.WriteLine("Nilai Terbesar " + a);
        } 
        else if (a < b && b < c)
        {
            Console.WriteLine("Nilai Terbesar " + c);
        }
        else
        {
            Console.WriteLine("Nilai Terbesar " + b);
        }
    } 
}

public class SimpleDataBase<T>
{
    List<T> storedData;
    List<DateTime> inputDates;

    public SimpleDataBase()
    {
        storedData = new List<T>();
        inputDates = new List<DateTime>();
    }

    public void AddNewData(T newData)
    {
        storedData.Add(newData);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++) {
            Console.WriteLine("Data " + (i+1) + " berisi: " + storedData[i] +
                " yang disimpan pada waktu UTC: " + inputDates[i]);
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        PemrosesanData data = new PemrosesanData();
        data.DapatkanNilaiTerbesar<int>(10, 30, 22);
        
        SimpleDataBase<int> dataBase = new SimpleDataBase<int>();
        dataBase.AddNewData (10);
        dataBase.AddNewData (30);
        dataBase.AddNewData (22);

        dataBase.PrintAllData();
    }
}
