using CompSci.Domain.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;

namespace CompSci.Domain.Infrastructure.Repository;

public interface IAppConfigRepository
{
    List<AppConfig> All();
    AppConfig? Find(int? id);
    AppConfig? FindBySlug(string? slug);
    AppConfig? Create(AppConfig entity);
    AppConfig? Update(AppConfig entity);
    bool Delete(int? id);
    bool Status(int? id, bool active);
}
public class AppConfigRepository(CompSciContext apiCoreContext) : IAppConfigRepository
{
    public List<AppConfig> All()
    {
        return (apiCoreContext.AppConfig ?? throw new Except(ErrorHttp.DbQueryRunFailed)).Where(a => a.Deleted == false || a.Deleted == null).ToListAsync().Result;
    }

    public AppConfig? Find(int? id)
    {
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbQueryRunFailed);
        return apiCoreContext.AppConfig.FindAsync(id).Result;
    }
    
    public AppConfig? FindBySlug(string? slug)
    {
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbQueryRunFailed);
        return slug == null ? null : apiCoreContext.AppConfig.FirstOrDefault(a => a.Slug == slug && a.Active == true && a.Deleted != true);
    }

    public AppConfig? Create(AppConfig entity)
    {
        entity.Active = true;
        entity.Deleted = false;
        entity.DateCreated = DateTime.Now;
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbCreateError);
        apiCoreContext.AppConfig.Add(entity);
        var result = apiCoreContext.SaveChangesAsync().Result;
        return result > 0 ? entity : null;
    }

    public AppConfig? Update(AppConfig entity)
    {
        entity.DateUpdated = DateTime.Now;
        entity.UpdatedBy = "USER";
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbCreateError);
        apiCoreContext.AppConfig.Update(entity);
        var result = apiCoreContext.SaveChangesAsync().Result;
        return result > 0 ? entity : null;
    }

    public bool Delete(int? id)
    {
        var entity = this.Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = false;
        entity.Deleted = true;
        entity.DateDeleted = DateTime.Now;
        entity.DeletedBy = "USER";
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbCreateError);
        apiCoreContext.AppConfig.Update(entity);
        var result =apiCoreContext.SaveChangesAsync().Result; return result > 0;
    }

    public bool Status(int? id, bool active)
    {
        var entity = this.Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = active;
        entity.DateUpdated = DateTime.Now;
        entity.UpdatedBy = "USER";
        if (apiCoreContext.AppConfig == null) throw new Except(ErrorHttp.DbCreateError);
        apiCoreContext.AppConfig.Update(entity);
        var result =apiCoreContext.SaveChangesAsync().Result; return result > 0;
    }
}