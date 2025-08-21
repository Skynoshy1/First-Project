using NUnit.Framework;
using System.Linq;

namespace Identifiable_Object
{
    public class Test_Command_Processor
    {
        private Player _player;
        private CommandProcessor _commandprocessor;
        private Location _hotel;
        private Location _beach;
        private Path _west;
        private Item _vase;
        [SetUp]
        public void Setup()
        {
            _player = new Player("Khang", "A extremely strong and brave soldier");

            _hotel = new Location(new string[] { "hotel" }, "a hotel", "A beautiful hotel");
            _beach = new Location(new string[] { "beach" }, "a beach", "A sunny and cool beach");

            _west = new Path(new string[] { "west" }, "west path", "A path leading to the west",_beach);
            _hotel.AddPath(_west);

            _beach.AddPath(new Path(new string[] { "ease" }, "east path", "A path leading to the east", _hotel));

            _player.Location = _hotel;

            _vase = new Item(new string[] { "vase" }, "a vase", "an old vase from a long time ago, maybe we should not touch it");
            _hotel.Inventory.Put(_vase);
            _commandprocessor = new CommandProcessor();    
        }

        [Test]
        public void ExecuteLookCommand()
        {
            string[] command = { "look", "at", "vase"};
            string result = _commandprocessor.Execute(_player, command);

            StringAssert.Contains("an old vase from a long time ago, maybe we should not touch it", result);
        }
        [Test]
        public void ExecuteMoveCommand()
        {
            string[] command = { "move", "west" };

            string result = _commandprocessor.Execute(_player, command);

            StringAssert.Contains("You chose to go west and arrived at a beach.", result);

            Assert.AreEqual(_beach, _player.Location);
        }

        [Test]
        public void ReturnUnknowCommand()
        {
            string[] command = { "invalid", "command" };
            string result = _commandprocessor.Execute(_player,command);

            StringAssert.Contains("We did not quite get what you want, can you enter the command again?", result);
        }
        [Test]
        public void Quit()
        {
            string[] command = { "quit" };

            string result = _commandprocessor.Execute(_player, command);

            StringAssert.Contains($"Goodbye {_player.Name}, hope to see you again soon", result);
        }
    }
}