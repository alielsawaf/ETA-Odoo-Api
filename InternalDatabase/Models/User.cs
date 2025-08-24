using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalDatabase.Models
{
    public class User : Base
    {
        public string Name { get; set; }
        public string Password { get; set; }
    }
}
