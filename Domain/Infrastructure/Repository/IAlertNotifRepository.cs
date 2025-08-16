using CompSci.Domain.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;

namespace CompSci.Domain.Infrastructure.Repository;

public interface IAlertNotifRepository
{
    List<AlertNotif> All();
    AlertNotif? Find(int? id);
    bool Create(AlertNotif entity);
    bool Update(AlertNotif entity);
    bool Delete(int? id);
    bool Status(int? id, bool active);
}

public class AlertNotifRepository(CompSciContext compSciContext) : IAlertNotifRepository
{
    public List<AlertNotif> All()
    {
        return (compSciContext.AlertNotif ?? throw new Except(ErrorHttp.DbQueryRunFailed)).Where(a => a.Deleted == false || a.Deleted == null).ToListAsync().Result;
    }

    public AlertNotif? Find(int? id)
    {
        if (compSciContext.AlertNotif == null) throw new Except(ErrorHttp.DbQueryRunFailed);
        return compSciContext.AlertNotif.FindAsync(id).Result;
    }

    public bool Create(AlertNotif entity)
    {
        entity.Active = true;
        entity.Deleted = false;
        entity.DateCreated = DateTime.Now;
        if (compSciContext.AlertNotif == null) throw new Except(ErrorHttp.DbCreateError);
        compSciContext.AlertNotif.Add(entity);
        var result = compSciContext.SaveChangesAsync().Result; return result > 0;
    }

    public bool Update(AlertNotif entity)
    {
        entity.DateUpdated = DateTime.Now;
        compSciContext.Entry(Find(entity.Id) ?? throw new Except(ErrorHttp.DbUpdateError)).CurrentValues.SetValues(entity);
        var result = compSciContext.SaveChangesAsync().Result; return result > 0;
    }

    public bool Delete(int? id)
    {
        var entity = this.Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = false;
        entity.Deleted = true;
        entity.DateDeleted = DateTime.Now;
        compSciContext.Entry(Find(entity.Id) ?? throw new Except(ErrorHttp.DbUpdateError)).CurrentValues.SetValues(entity);
        var result =compSciContext.SaveChangesAsync().Result; return result > 0;
    }

    public bool Status(int? id, bool active)
    {
        var entity = this.Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = active;
        entity.DateUpdated = DateTime.Now;
        compSciContext.Entry(Find(entity.Id) ?? throw new Except(ErrorHttp.DbUpdateError)).CurrentValues.SetValues(entity);
        var result =compSciContext.SaveChangesAsync().Result; return result > 0;
    }
}