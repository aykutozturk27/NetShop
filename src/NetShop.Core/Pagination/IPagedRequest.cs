namespace NetShop.Core.Pagination
{
	public interface IPagedRequest
	{
		int Page { get; }
		int PageSize { get; }
	}
}
