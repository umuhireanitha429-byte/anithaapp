using System.Collections.Generic;

namespace anithaapp.Models
{
    public class jokes
    {
      public string Id { get; set; }
        public string jokesQuesition{ get; set; }
        public string jockeAnswer { get; set; }
        public int likes { get; set; } = 0;

        // Navigation collection for comments
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
