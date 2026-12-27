using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Models
{
    public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount) {

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
