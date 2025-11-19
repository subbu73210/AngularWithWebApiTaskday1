using System.Data;
using AngularWithWebApiTaskday1.Models;
using AngularWithWebApiTaskday1.Repository.Interface;
using Microsoft.Data.SqlClient;

namespace AngularWithWebApiTaskday1.Repository.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;
        public EmployeeRepository(IConfiguration configuration) 
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AddEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@DateOfJoining", employee.DateOfJoining);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@iSActive", employee.iSActive);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                employee.Id = Convert.ToInt32(result);
            }

            return employee;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                int rows = Convert.ToInt32(result);

                return rows > 0;
            }
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
           var employees = new List<Employee>();
            using(SqlConnection connection=new SqlConnection(_connectionString))
            {
                using(SqlCommand command=new SqlCommand("sp_GetAllEmployees", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    await connection.OpenAsync();
                    using(SqlDataReader reader= await command.ExecuteReaderAsync())
                    {
                        while(reader.Read())
                        {
                            Employee employee = new Employee
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                EmployeeName = reader["EmployeeName"].ToString(),
                                Department = reader["Department"].ToString(),
                                DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"]),
                                Salary = Convert.ToDouble(reader["Salary"]),
                                Email = reader["Email"].ToString(),
                                iSActive = Convert.ToInt32(reader["iSActive"])
                            };
                            employees.Add(employee);
                        }
                    }
                }
            }
            return employees;
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            Employee? employee = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        employee = new Employee
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            EmployeeName = reader["EmployeeName"].ToString(),
                            Department = reader["Department"].ToString(),
                            DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"]),
                            Salary = Convert.ToDouble(reader["Salary"]),
                            Email = reader["Email"].ToString(),
                            iSActive = Convert.ToInt32(reader["iSActive"])
                        };
                    }
                }
            }

            return employee;
        }

        public async Task<Employee?> UpdateEmployeeAsync(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@DateOfJoining", employee.DateOfJoining);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@iSActive", employee.iSActive);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                int rows = Convert.ToInt32(result);

                if (rows == 0)
                    return null;
            }

            return employee;
        }
    }
    
}
