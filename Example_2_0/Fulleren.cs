using OpenTK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example_2_0
{
    internal class Fulleren
    {
        int Count
        {
            get;
        }

        string TableName
        {
            get;
        }

        Vector3[] atomPosition;
        List<Vector2> connexion;

        float biaisX = 0;
        float biaisY = 0;
        float biaisZ = 0;

        public Fulleren(int count, string tableName, float biaisX, float biaisY, float biaisZ)
        {
            Count = count;
            TableName = tableName;
            this.biaisX = biaisX;
            this.biaisY = biaisY;
            this.biaisZ = biaisZ;

            atomPosition = new Vector3[count];
            connexion = new List<Vector2>(count);
        }
    }
}
