using AdmisionsService.Application.Dtos.Admisions;
using AdmisionsService.Domain;

namespace AdmisionsService.Application;

public static class AdmissionQuery
{
    public static IQueryable<Admission> ApplyFilters(IQueryable<Admission> query, AdmissionsQueryParams p)
    {
        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            var search = p.Search.Trim().ToLower();

            query = query.Where(x =>
                x.ApplicantFullName.ToLower().Contains(search));
        }
        
        if (p.ProgramId.HasValue)
        {
            query = query.Where(x => x.ProgramId == p.ProgramId);
        }
        
        if (p.FacultyIds != null && p.FacultyIds.Count > 0)
        {
            query = query.Where(x => p.FacultyIds.Contains(x.FacultyId));
        }
        
        if (p.Status.HasValue)
        {
            query = query.Where(x => x.Status == p.Status);
        }
        
        if (p.OnlyWithoutManager)
        {
            query = query.Where(x => x.ManagerId == null);
        }
        else
        {
            query = query.Where(x => x.ManagerId != null);
        }

        if (p.ManagerId.HasValue)
        {
            query = query.Where(x => x.ManagerId == p.ManagerId);
        }

        return query;
    }

    public static IQueryable<Admission> ApplySorting(IQueryable<Admission> query, AdmissionsQueryParams p)
    {
        query = p.SortByUpdatedAt?.ToLower() switch
        {
            "asc"  => query.OrderBy(x => x.UpdatedAt),
            "desc" => query.OrderByDescending(x => x.UpdatedAt),
            _      => query.OrderByDescending(x => x.UpdatedAt)
        };

        return query;
    }

    public static IQueryable<Admission> ApplyPagination(IQueryable<Admission> query, AdmissionsQueryParams p)
    {
        var skip = (p.Page - 1) * p.PageSize;

        query = query
            .Skip(skip)
            .Take(p.PageSize);

        return query;
    }
}
