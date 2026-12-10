/*
=============
🏆 Ejercicio
=============
*/

// 1. Crear una clase base "Employee" con las siguientes propiedades protegidas:
//    - Name (string)
//    - Salary (double)
//    - Position (string)
//
// 2. Implementar un constructor en "Employee" que inicialice sus valores.
//
// 3. Agregar un método virtual "CalculateBonus()" que retorne un bono del 5% del salario.
//
// 4. Agregar un método "ShowInfo()" que muestre los detalles del empleado:
//    - Nombre
//    - Cargo
//    - Salario
//    - Bono calculado
//
// 5. Crear dos clases derivadas de "Employee":
//    - "TeamLeader": Su bono es del 10% del salario.
//    - "Developer": Su bono es del 7% del salario.
//
// 6. Instanciar una lista de empleados con al menos los siguientes datos:
//    - Carlos (Team Leader, 5000)
//    - Ana (Developer, 4000)
//    - Laura (Team Leader, 6000)
//    - Luis (Developer, 3500)
//
// 7. Recorrer la lista de empleados y mostrar la información de cada uno con el método "ShowInfo()".
namespace HelloApp;

public static partial class Program
{
    private static void ShowEmployeesInfo()
    {
        List<Employee> employees = 
        [
            new TeamLeader("Carlos", "Team Leader", 5000),
            new Developer("Ana", "Developer", 4000),
            new TeamLeader("Laura", "Tean Leader", 6000),
            new Developer("Luis", "Developer", 3500)
        ];
        
        employees.ForEach(employee => employee.ShowInfo());
    }
}

public class Employee(string name, string position, decimal salary)
{
    // Properties
    protected string Name { get; set; } = name;
    protected string Position { get; set; } = position;
    protected decimal Salary
    {
        get;
        set
        {
            if (value <= 0) throw new ArgumentException("El salario de un empleado no puede ser negativo o cero");
            field = value;
        }
    } = salary;
    
    // Methods
    public virtual decimal CalculateBonus() => 0.05M * Salary;
    public void ShowInfo() => WriteLine($"Información del empleado {Name}: \n *Puesto: {Position} \n *Salario: {Salary:C} \n *Bono: {CalculateBonus():C}");
}

public class TeamLeader(string name, string position, decimal salary) : Employee(name, position, salary)
{
    public override decimal CalculateBonus() => 0.1M * Salary;
}

public class Developer(string name, string position, decimal salary) : Employee(name, position, salary)
{
    public override decimal CalculateBonus() => 0.07M * Salary;
}