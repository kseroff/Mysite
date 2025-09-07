using System.Collections.Generic;

namespace MySite.Core.ViewModel
{
    public class EditUserRolesModel
    {
        public string UserId { get; set; }
        public List<string> RoleIdsToAdd { get; set; }
        public List<string> RoleIdsToRemove { get; set; }
    }
}
