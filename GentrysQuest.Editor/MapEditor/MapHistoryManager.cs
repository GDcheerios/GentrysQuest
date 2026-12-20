using GentrysQuest.Game.Map;
using osu.Framework.Logging;

namespace GentrysQuest.Editor.MapEditor
{
    public class MapHistoryManager
    {
        private int currentIndex = 0;
        private int size = 0;

        /// <summary>
        /// This is the reference of a map object so we can access it for modification.
        /// </summary>
        private readonly List<MapObject> referenceHistory = [];

        /// <summary>
        /// This is the data history of a map object so we can access the data overtime.
        /// </summary>
        private readonly List<string> dataHistory = [];

        /// <summary>
        /// This is the change history of a map object so we can access the change overtime.
        /// </summary>
        private readonly List<HistoryType> changeTypeHistory = [];

        private readonly MapScene mapScene;

        public MapHistoryManager(MapScene mapScene) => this.mapScene = mapScene;

        public void AddHistory(MapObject mapObject, HistoryType type = HistoryType.Data)
        {
            while (currentIndex < size)
            {
                referenceHistory.RemoveAt(size - 1);
                dataHistory.RemoveAt(size - 1);
                changeTypeHistory.RemoveAt(size - 1);
                size--;
            }

            referenceHistory.Add(mapObject);
            dataHistory.Add(mapObject.ToJson());
            changeTypeHistory.Add(type);
            currentIndex++;
            size++;
        }

        /// <summary>
        /// Undo the last action.
        /// </summary>
        public void Undo()
        {
            if (currentIndex <= 0) return;

            Logger.Log($"Undo {currentIndex} - {changeTypeHistory[currentIndex - 1]}[{referenceHistory[currentIndex - 1].Name}]");

            switch (getType())
            {
                case HistoryType.Create:
                    handleDelete();
                    break;

                case HistoryType.Delete:
                    handleCreate();
                    break;

                case HistoryType.Data:
                    handleData();
                    break;
            }

            currentIndex--;
        }

        /// <summary>
        /// Redo last action.
        /// </summary>
        public void Redo()
        {
            if (currentIndex >= size) return;

            currentIndex++;

            Logger.Log($"Redo {currentIndex} - {changeTypeHistory[currentIndex - 1]}[{referenceHistory[currentIndex - 1].Name}]");

            switch (getType())
            {
                case HistoryType.Create:
                    handleCreate();
                    break;

                case HistoryType.Data:
                    handleData();
                    break;

                case HistoryType.Delete:
                    handleDelete();
                    break;
            }
        }

        private void handleDelete() => mapScene.GetMap().RemoveObject(referenceHistory[currentIndex - 1]);

        private void handleCreate()
        {
            MapObject obj = new MapObject();
            obj.FromJson(getData());
            referenceHistory[currentIndex - 1] = obj;
            mapScene.GetMap().AddObject(getReference());
        }

        private void handleData() => getReference().FromJson(getData());

        private MapObject getReference() => referenceHistory[currentIndex - 1];
        private string getData() => dataHistory[currentIndex - 1];
        private HistoryType getType() => changeTypeHistory[currentIndex - 1];
    }
}
