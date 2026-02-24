using Dapper;
using Microsoft.EntityFrameworkCore;

public class StudentService
{
    private readonly AppDbContext _context;
    private readonly DapperContext _dapper;

    public StudentService(AppDbContext context, DapperContext dapper)
    {
        _context = context;
        _dapper = dapper;
    }


    public async Task AddStudent(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

   
    public async Task UpdateStudent(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }


    public async Task DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Student>> GetAllStudents()
    {
        var query = "SELECT * FROM Students";
        using var connection = _dapper.CreateConnection();
        return await connection.QueryAsync<Student>(query);
    }

    
    public async Task<Student> GetStudentById(int id)
    {
        var query = "SELECT * FROM Students WHERE Id = @Id";
        using var connection = _dapper.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Student>(query, new { Id = id });
    }
}