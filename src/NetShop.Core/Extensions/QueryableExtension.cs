using Microsoft.EntityFrameworkCore;

namespace NetShop.Core.Extensions;

public static class QueryableExtension
{
	public static IQueryable<T> Page<T>(this IQueryable<T> query, int page, int pageSize)
		=> query.Skip((page - 1) * pageSize).Take(pageSize);

	public static IQueryable<T> SortBy<T>(this IQueryable<T> query, string? sort, Func<IQueryable<T>, IOrderedQueryable<T>> defaultOrder)
	{
		if (string.IsNullOrWhiteSpace(sort))
			return defaultOrder(query);

		var desc = sort.StartsWith("-");
		var field = desc ? sort[1..] : sort;

		return (field.ToLower()) switch
		{
			"name" => desc ? query.OrderByDescending(e => EF.Property<object>(e, "Name"))
						   : query.OrderBy(e => EF.Property<object>(e, "Name")),
			"price" => desc ? query.OrderByDescending(e => EF.Property<object>(e, "Price"))
							: query.OrderBy(e => EF.Property<object>(e, "Price")),
			_ => defaultOrder(query)
		};
	}
}
