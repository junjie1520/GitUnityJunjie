using System;
using UnityEngine;

public struct SaveData 
{
    [Serializable]
    public struct ConstructionData
    {
        public SOConstruction.ConstructionType type;
        public int level;
        public Vector3 position;

        public ConstructionData(ConstructionBehaviour construction)
        {
            type = construction.Construction.Type;
            position = construction.transform.position;
            level = construction.Level;
        }
    }

    public ConstructionData[] constructionDatas;
    public int HPBase;
    public int money;
    public int wave;

    public SaveData(ConstructionBehaviour[] constructions, int hp, int m, int w)
    {
        constructionDatas = new ConstructionData[constructions.Length];
        for (int i = 0; i != constructions.Length; i++)
        {
            constructionDatas[i] = new ConstructionData(constructions[i]);
        }
        HPBase = hp;
        money = m;
        wave = w;
    }
}
