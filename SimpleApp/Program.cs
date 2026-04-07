Console.WriteLine("=== AVERAGE GRADE CALCULATOR ===");

Console.Write("Enter student name: ");
string name = Console.ReadLine();

Console.Write("Enter Prelim grade: ");
double prelim = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Midterm grade: ");
double midterm = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Final grade: ");
double finals = Convert.ToDouble(Console.ReadLine());

double average = (prelim + midterm + finals) / 3;

string remarks;
if (average >= 75)
{
    remarks = "PASSED";
}
else
{
    remarks = "FAILED";
}

Console.WriteLine();
Console.WriteLine("Student Name: " + name);
Console.WriteLine("Average Grade: " + average.ToString("F2"));
Console.WriteLine("Remarks: " + remarks);

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

Console.WriteLine("Thank you for using the system!");