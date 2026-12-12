using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEngine;

namespace UltimateTicTacToe
{
    
    public class GameSettings : Singleton<GameSettings>
    {

        [System.Serializable]
        public class GameData
        {
            public bool bSoundOn = true;
            public bool bMusicOn = true;
            public int difficulty = 0;
            public bool bSubscriptionActive = false;
            public bool bSaveDataFound = false;
            public override string ToString()
            {
                return "sound>>" + bSoundOn + " music>>" + bMusicOn + " diffic>>" + difficulty + " subs>>" + bSubscriptionActive
                    + " fnd>>" + bSaveDataFound;
            }
        }
        
        [System.Serializable]
        public class GameData2
        {
            public string entryIndex = "0";
            public string extraData = "";
        }

        public bool BSoundOn
        {
            get { return _gameData.bSoundOn; }
            set { _gameData.bSoundOn = value;
                SaveData();
            }
        }

        

        public bool BMusicOn
        {
            get { return _gameData.bMusicOn; }
            set { _gameData.bMusicOn = value;
                SaveData();
            }
        }

        

        public int Difficulty
        {
            get { return _gameData.difficulty; }
            set { _gameData.difficulty = value;
                SaveData();
            }
        }

        
        public bool BSubscriptionActive
        {
            get
            {
                return _gameData.bSubscriptionActive;
            }
            set
            {
                bool prevValue = _gameData.bSubscriptionActive;
                _gameData.bSubscriptionActive = value;                
                SaveData();
                statusText.text = "subs>>" + _gameData.bSubscriptionActive;
                if (prevValue != value)
                {
                    EventManager.Instance.InvokeSubscriptionStateChangedEvent();
                }
            }
        }

        public int EntryIndex
        {
            get
            {
                int index;
                bool bSuccess = int.TryParse(_gameData2.entryIndex, out index);
                if(bSuccess)
                {
                    return index;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                _gameData2.entryIndex = value.ToString();
                SaveData2();
            }
        }

        public TMP_Text statusText;

        public void SaveData()
        {
            string fileName = Application.persistentDataPath
                    + System.IO.Path.DirectorySeparatorChar
                    + "data";
            //  System.Environment.SetEnvironmentVariable("MONO_REFLECTION_SERIALIZER", "yes");
            FileStream fStream = File.Create(fileName);
          /*  if (persistData == null)
            {
                persistData = new PersistData(20);
            }*/

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fStream, _gameData);
            fStream.Close();

        }

        public void SaveData2()
        {
            string fileName = Application.persistentDataPath
                    + System.IO.Path.DirectorySeparatorChar
                    + "data2";
            //  System.Environment.SetEnvironmentVariable("MONO_REFLECTION_SERIALIZER", "yes");
            FileStream fStream = File.Create(fileName);
            /*  if (persistData == null)
              {
                  persistData = new PersistData(20);
              }*/

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fStream, _gameData2);
            fStream.Close();
        }

        public void LoadData()
        {
            _gameData = new GameData();
            _gameData2 = new GameData2();

            string fileName = Application.persistentDataPath
                   + Path.DirectorySeparatorChar
                   + "data";

            string fileName2 = Application.persistentDataPath
                   + Path.DirectorySeparatorChar
                   + "data2";

            Debug.Log(fileName);
            System.Environment.SetEnvironmentVariable("MONO_REFLECTION_SERIALIZER", "yes");


            if (File.Exists(fileName))
            {
                FileStream fStream = File.Open(fileName, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                _gameData = (GameData)bf.Deserialize(fStream);
                _gameData.bSaveDataFound = true;
                fStream.Close();
            }

            if (File.Exists(fileName2))
            {
                FileStream fStream = File.Open(fileName2, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                _gameData2 = (GameData2)bf.Deserialize(fStream);
                fStream.Close();
            }

        }

        public GameData GetGameData()
        {
            return _gameData;
        }

        GameData _gameData = null;
        GameData2 _gameData2 = null;
        protected override void Awake()
        {
            Application.targetFrameRate = 60;
            base.Awake();
            LoadData();
            statusText.text = "subs>>" + _gameData.bSubscriptionActive;
        }

        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }

}