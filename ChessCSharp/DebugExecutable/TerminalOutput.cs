using ChessCSharp.Pieces;
using System.Text;

namespace ChessCSharp
{

    public class TerminalOutput {

        #region METHODS

        public static char alphaRepOfPiece(ChessPiece piece) {
            if (piece is Pawn) {
                if (piece.getColor() == Color.white) return 'P';
                else return 'p';
            }
            else if (piece is Rook) {
                if (piece.getColor() == Color.white) return 'R';
                else return 'r';
            }
            else if (piece is Knight) {
                if (piece.getColor() == Color.white) return 'H';
                else return 'h';
            }
            else if (piece is Bishop) {
                if (piece.getColor() == Color.white) return 'B';
                else return 'b';
            }
            else if (piece is King) {
                if (piece.getColor() == Color.white) return 'K';
                else return 'k';
            }
            else if (piece is Queen) {
                if (piece.getColor() == Color.white) return 'Q';
                else return 'q';
            }
            else if (piece is NoPiece) return ' ';

            return '?';
        }

        public static void requestInput(Board board, string errorMessage = "") {
            string currentPlayer = board.isWhiteTurn() ? "white" : "black";

            StringBuilder sstream = new StringBuilder();
            sstream.Append("\nIt is " + currentPlayer + "'s turn.\n");
            if (!errorMessage.Equals("")) {
                sstream.Append(errorMessage + "\n");
            }
            sstream.Append("Please input your move in the format of piece coordinates then desired move coordinates\n" +
                            "(ex. a2 a4)\n" +
                            "using a valid character a-h followed by a digit 1-8\n");

            Console.WriteLine(sstream.ToString());
        }

        static string[] inputs;
        static int inputIndex = 0;

        // returns an array where the first element is the piece and the second is the target destination
        public static string[] scanInput(Board board, string errorMessage = "") {
            bool validCoordinates = false;
            bool firstRequest = true;
            string[] input = new string[2];

            requestInput(board, errorMessage);
            while (!validCoordinates) {
                if (!firstRequest) {
                    requestInput(board, "Your previous input was not a coordinate on the board.");
                }
                else {
                    firstRequest = false;
                }

                // obtain the next line of input
                while (inputs == null || inputIndex > inputs.Length - 1) {
                    string buffer = Console.ReadLine();
                    if (buffer != null) {
                        inputs = buffer.Split();
                    }
                    inputIndex = 0;
                }

                if (inputIndex < inputs.Length) {
                    input[0] = inputs[inputIndex];
                    inputIndex++;
                }
                if (inputIndex < inputs.Length) {
                    input[1] = inputs[inputIndex];
                    inputIndex++;
                }

                validCoordinates = (new Coordinate(input[0]).isValidCoordinate() &&
                    new Coordinate(input[1]).isValidCoordinate()) || 
                    (input[0].ToLower() == "quit");
            }

            Console.WriteLine("Attempting to use coordinates: (" + input[0] + ", " + input[1] + ")\n");
            return input;
        }

        public static string outputBoard(Board board) {
            bool reverse = board.isWhiteTurn() ? false : true;

            StringBuilder output = new StringBuilder();
            if (!reverse) {
                output.Append("    a   b   c   d   e   f   g   h  ");
                output.Append("\n  +---+---+---+---+---+---+---+---+\n");
                for (int i = 0; i < 8; i++) {
                    output.Append((8 - i).ToString() + " | ");
                    for (int j = 0; j < 8; j++) {
                        ChessPiece piece = board.cloneFromIndex(i, j);
                        output.Append(alphaRepOfPiece(piece));
                        output.Append(" | ");
                    }
                    output.Append((8 - i).ToString());
                    output.Append("\n  +---+---+---+---+---+---+---+---+\n");
                }
                output.Append("    a   b   c   d   e   f   g   h  ");
            }
            else {
                output.Append("    h   g   f   e   d   c   b   a  ");
                output.Append("\n  +---+---+---+---+---+---+---+---+\n");
                for (int i = 7; i >= 0; i--) {
                    output.Append((8 - i).ToString() + " | ");
                    for (int j = 7; j >= 0; j--) {
                        ChessPiece piece = board.cloneFromIndex(i, j);
                        output.Append(alphaRepOfPiece(piece));
                        output.Append(" | ");
                    }
                    output.Append((8 - i).ToString());
                    output.Append("\n  +---+---+---+---+---+---+---+---+\n");
                }
                output.Append("    h   g   f   e   d   c   b   a  ");
            }

            return output.ToString();
        }

        public static bool askContinuePlaying() {
            string buffer;
            Console.WriteLine("Would you like to play some pass-and-play chess? (Yes/No)");
            buffer = Console.ReadLine();
            while (buffer == null || (!buffer.ToLower().Equals("yes") && !buffer.ToLower().Equals("yes"))) {
                Console.WriteLine("Sorry that wasn't a valid input.");
                Console.WriteLine("Would you like to play some pass-and-play chess? (Yes/No)");
                buffer = Console.ReadLine();
            }
            return (buffer.ToLower().Equals("yes")) ? true : false;
        }
        #endregion

        public static void Main(string[] args) {
            bool continuePlaying = askContinuePlaying();

            while (continuePlaying) {

                Board board = new Board();

                Console.WriteLine("\n" + outputBoard(board) + "\n");
                string[] input = scanInput(board);

                while (!board.isGameOver() && input[0] != "quit") {
                    if (board.takeTurn(input[0], input[1]) && !board.isGameOver()) {
                        Console.WriteLine(outputBoard(board) + "\n");
                        input = scanInput(board);
                    }
                    else if (!board.isGameOver()){
                        Console.WriteLine(outputBoard(board) + "\n");
                        input = scanInput(board, "Sorry, that was an invalid move (either because it put you at check or that piece can't move like that).");
                    }
                }

                Console.WriteLine("\n" + outputBoard(board) +  "\nGame over! Checkmate!");
                continuePlaying = askContinuePlaying();
            }
        }
    }
}
