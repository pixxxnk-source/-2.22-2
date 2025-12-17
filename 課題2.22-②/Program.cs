using System;
class Report
{
    public string Name { get; }
    public int HoursWorked { get; }

    public Report(string name, int hoursWorked)
    {
        Name = name;
        HoursWorked = hoursWorked;
    }
}
interface IBillable
{
    int CostForDay(int hours);
    string EmployeeSuffix { get; } 
}
class FullTimeEmployee : IBillable
{
    private const int HourlyWage = 100;
    private const int RegularHours = 8;
    private const double OvertimeRate = 1.25;
    public string EmployeeSuffix => "(正)";
    public int CostForDay(int hours)
    {
        if (hours <= RegularHours)
        {
            return hours * HourlyWage;
        }
        int overtime = hours - RegularHours;
        int regularPay = RegularHours * HourlyWage;
        int overtimePay = (int)(overtime * HourlyWage * OvertimeRate);

        return regularPay + overtimePay;
    }
}
class ContractEmployee : IBillable
{
    private const int HourlyWage = 120;
    private const int RegularHours = 8;
    private const double OvertimeRate = 1.25;
    public string EmployeeSuffix => "(契)";
    public int CostForDay(int hours)
    {
        if (hours <= RegularHours)
        {
            return hours * HourlyWage;
        }
        int overtime = hours - RegularHours;
        int regularPay = RegularHours * HourlyWage;
        int overtimePay = (int)(overtime * HourlyWage * OvertimeRate);

        return regularPay + overtimePay;
    }
}
class PayrollPrinter
{
    public void Print(Report report, IBillable employee)
    {
        int dailyWage = employee.CostForDay(report.HoursWorked);

        Console.WriteLine($"名前：{report.Name}{employee.EmployeeSuffix}");
        Console.WriteLine($"勤務時間：{report.HoursWorked}時間");
        Console.WriteLine($"日給：{dailyWage:N0}円");
        Console.WriteLine("ーーーーーーーーーーー");
    }
}
class Program
{
    static void Main()
    {
        PayrollPrinter printer = new PayrollPrinter();

        // 正社員：梅原
        Report umehara = new Report("梅原", 10);
        IBillable fullTime = new FullTimeEmployee();
        printer.Print(umehara, fullTime);

        // 契約社員：橋本
        Report hashimoto = new Report("橋本", 10);
        IBillable contract = new ContractEmployee();
        printer.Print(hashimoto, contract);
    }
}
