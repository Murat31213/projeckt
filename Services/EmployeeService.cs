using Microsoft.EntityFrameworkCore;
using proekt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace proekt.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Position)
                .ToListAsync();
        }

        public async Task AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Attach(employee);
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            
            var stub = new Employee { Id = employee.Id };
            _context.Entry(stub).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Employees.CountAsync();
        }

        public async Task EnsureSeedAsync()
        {
            try
            {
                if (!await _context.Database.CanConnectAsync())
                    return;

                if (await _context.Employees.AnyAsync())
                    return;

                
                var department = await _context.Departments.FirstOrDefaultAsync();
                if (department == null)
                {
                    department = new Department { Name = "Отдел кадров" };
                    _context.Departments.Add(department);
                    await _context.SaveChangesAsync();
                }

                var position = await _context.Positions.FirstOrDefaultAsync();
                if (position == null)
                {
                    position = new Position { Title = "Инспектор", Salary = 50000m };
                    _context.Positions.Add(position);
                    await _context.SaveChangesAsync();
                }

                var today = DateOnly.FromDateTime(DateTime.Today);
                var emp = new Employee
                {
                    FullName = "Иванов Иван Иванович",
                    BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-30)),
                    HireDate = today,
                    DepartmentId = department.Id,
                    PositionId = position.Id
                };
                _context.Employees.Add(emp);
                await _context.SaveChangesAsync();
            }
            catch
            {
                
            }
        }
    }
}
