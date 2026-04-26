using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;

namespace GamePrototype.Utils
{
    public static class HardDungeonBuilder
    {
        public static DungeonRoom HardBuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactoryHard.CreateHardGoblinEnemy());
            var monsterRoom2 = new DungeonRoom("Monster", UnitFactoryHard.CreateHardGoblinEnemy());
            var monsterRoom3 = new DungeonRoom("Monster", UnitFactoryHard.CreateHardGoblinEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var emptyRoom2 = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone("Stone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone1"));

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);
            enter.TrySetDirection(Direction.Forward, monsterRoom2);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom2.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom2.TrySetDirection(Direction.Right, emptyRoom2);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            emptyRoom2.TrySetDirection(Direction.Left, monsterRoom3);

            monsterRoom3.TrySetDirection(Direction.Forward, finalRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
