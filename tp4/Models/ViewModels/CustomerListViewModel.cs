using System.Collections.Generic;
using System.Linq;
namespace AssetStore.Models.ViewModels
{
    public class MemberListViewModel
    {
        public List<Member> Members { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SearchString { get; set; }
    }
}
