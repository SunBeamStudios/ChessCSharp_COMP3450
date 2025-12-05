using System;
using System.Collections.Generic;
using System.Text;

namespace ChessCSharp {
    public class Coordinate {
        private int _i;
        private int _j;

        public Coordinate(int i, int j) {
            _i = i;
            _j = j;
        }
        public Coordinate(string coordinateString) {
            if (coordinateString != null && coordinateString.Length > 1) {
                _i = 8 - (coordinateString[1] - '0');
                _j = char.ToLower(coordinateString[0]) - 'a';
            }
            else {
                _i = -1;
                _j = -1;
            }
        }

        public bool isEqualTo(Coordinate other) {
            return (_i == other._i) && (_j == other._j);
        }

        public int getI() { 
            return _i;
        }
        public int getJ() {
            return _j;
        }

        public string coordinateToString() {
            string s = ((char)('a' + _j)).ToString() + (8 - _i).ToString();
            return s;
        }

        public bool isValidCoordinate() {
            return (_i < 8 &&
                    _j < 8 &&
                    _i >= 0 &&
                    _j >= 0);
        }
    }
}
