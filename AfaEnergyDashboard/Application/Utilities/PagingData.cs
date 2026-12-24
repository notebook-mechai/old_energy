

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class PagingData
    {
        public static OutPagingData Calc(long CountAllItem, int page, int take)
        {
            try
            {
                int _skip = 0;
                page = page <= 0 ? 1 : page;
                if (CountAllItem == 0)
                {
                    return new OutPagingData
                    {
                        CountAllItem = 0,
                        CountAllPage = 1,
                        Page = 1,
                        Take = take,
                        Skip = 0
                    };
                }

                int _countAllPage = (int)(Math.Ceiling((decimal)CountAllItem / take));
                if (CountAllItem < take)
                    take = (int)CountAllItem;

                if (page > _countAllPage)
                    page = _countAllPage;

                _skip = (int)((take * page) - take);
                if (_skip < 0)
                    _skip = 0;

                return new OutPagingData
                {
                    CountAllItem = CountAllItem,
                    CountAllPage = _countAllPage,
                    Page = page,
                    Skip = _skip,
                    Take = take
                };
            }
            catch (Exception)
            {
                return new OutPagingData
                {
                    CountAllItem = 0,
                    CountAllPage = 1,
                    Page = 1,
                    Take = take,
                    Skip = 0
                };
            }
        }
    }

    public class OutPagingData
    {
        public long CountAllItem { get; set; }
        public long CountAllPage { get; set; }
        public int Page { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
    }
}
