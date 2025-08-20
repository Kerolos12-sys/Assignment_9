using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Assignment_9
{
    internal class _3DPoint :IComparable<_3DPoint>, ICloneable
    {

        #region attributes
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        #endregion

        #region constructor
        public _3DPoint() : this(0, 0, 0) { }
        public _3DPoint(double x, double y) : this(x, y, 0) { }
        public _3DPoint(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        #endregion
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public int CompareTo(_3DPoint other)
        {
            if (X != other.X)
                return X.CompareTo(other.X);  
            return Y.CompareTo(other.Y);      
        }
        public object Clone()
        {
           
            return new _3DPoint(this.X, this.Y, this.Z);
        }
    }
}
