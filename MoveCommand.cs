using System;
using System.Linq;

namespace Identifiable_Object
{
    public class MoveCommand : Command
    {
        public MoveCommand() : base(new string[] { "move", "go", "head", "leave" })
        { 
        }

        public override string Execute(Player p, string[] text)
        {
            if (text.Length != 2)
            {
                return "I don't get how do you want to move, sorry!";
            }

            if (!this.AreYou(text[0]))
            {
                return "Your move command is currently wrong";
            }

            string direction = text[1].ToLower();

            Location Current = p.Location;

            if (Current == null)
            {
                return "You are currently not in anywhere to start moving";
            }

            Path path = Current.GetPath(direction);

            if (path == null)
            {
                return $"You cannot go {direction} from here.";
            }

            p.Location = path.Destination;

            return $"You chose to go {direction} and arrived at {p.Location.Name}.\n{p.Location.FullDescription}";
        }
    }
}
