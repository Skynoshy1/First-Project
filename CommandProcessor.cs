using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Identifiable_Object
{
    public class CommandProcessor
    {
        private List<Command> _commands;

        public CommandProcessor()
        {
            _commands = new List<Command>();

            _commands.Add(new LookCommand());
            _commands.Add(new MoveCommand());
        }

        public string Execute(Player p, string[] text)
        {
            if (text.Length == 0)
            {
                return "You entered a wrong command";
            }

            string commandidents = text[0].ToLower();

            Command command = _commands.FirstOrDefault(cmd => cmd.AreYou(commandidents));

            if (command != null)
            {
                return command.Execute(p, text);
            }

            else
            {
                if (commandidents == "quit")
                {
                    return $"Goodbye {p.Name}, hope to see you again soon";
                }
                else
                {
                    return "We did not quite get what you want, can you enter the command again?";
                }
            }
        }
    }
}
