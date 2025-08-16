using CompSci.Domain.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;

namespace CompSci.Domain.Infrastructure.Repository;

public interface IApiPermissionRepository
{
    List<ApiPermission> All();
    ApiPermission? Find(int? id);
    ApiPermission? FindByName(string? name);
    bool Create(ApiPermission entity);
    bool Update(ApiPermission entity);
    bool Delete(int? id);
    bool Status(int? id, bool active);
}

public class ApiPermissionRepository(CompSciContext compSciContext) : IApiPermissionRepository
{
     public List<ApiPermission> All()
    {
        return (compSciContext.ApiPermission ?? throw new Except(ErrorHttp.DbQueryRunFailed))
            .Where(a => a.Deleted != true).ToListAsync().Result;
    }

    public ApiPermission? Find(int? id)
    {
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbQueryRunFailed);
        return compSciContext.ApiPermission.FindAsync(id).Result;
    }

    public ApiPermission? FindByName(string? name)
    {
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbQueryRunFailed);
        return name != null
            ? compSciContext.ApiPermission
                .FirstOrDefault(a => a.Name == name && a.Deleted != true)
            : null;
    }

    public bool Create(ApiPermission entity)
    {
        entity.Active = true;
        entity.Deleted = false;
        entity.DateCreated = DateTime.Now;
        entity.CreatedBy = "USER";
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbCreateError);
        compSciContext.ApiPermission.Add(entity);
        var result = compSciContext.SaveChangesAsync().Result;
        return result > 0;
    }

    public bool Update(ApiPermission entity)
    {
        entity.DateUpdated = DateTime.Now;
        entity.UpdatedBy = "USER";
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbCreateError);
        compSciContext.ApiPermission.Update(entity);
        var result = compSciContext.SaveChangesAsync().Result;
        return result > 0;
    }

    public bool Delete(int? id)
    {
        var entity = Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = false;
        entity.Deleted = true;
        entity.DateDeleted = DateTime.Now;
        entity.DeletedBy = "USER";
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbCreateError);
        compSciContext.ApiPermission.Update(entity);
        var result = compSciContext.SaveChangesAsync().Result;
        return result > 0;
    }

    public bool Status(int? id, bool active)
    {
        var entity = Find(id);
        if (id == null || entity == null) throw new Except(ErrorHttp.NotFound);
        entity.Active = active;
        entity.DateUpdated = DateTime.Now;
        entity.UpdatedBy = "USER";
        if (compSciContext.ApiPermission == null) throw new Except(ErrorHttp.DbCreateError);
        compSciContext.ApiPermission.Update(entity);
        var result = compSciContext.SaveChangesAsync().Result;
        return result > 0;
    }
}