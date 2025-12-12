
using ScuolaMVC_aspnetcore.Data;
using ScuolaMVC_aspnetcore.Models;

public class StudenteRepository : Repository<Studente>, IStudenteRepository
{
    public StudenteRepository(ScuolaContext ctx) : base(ctx) {}
}
