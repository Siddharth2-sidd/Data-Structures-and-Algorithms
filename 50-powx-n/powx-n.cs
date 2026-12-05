public class Solution {
    public double MyPow(double x, int n) {
        long binaryform = n;
        bool isNegative = false;

        if (binaryform < 0) {
            isNegative = true;
            binaryform = -binaryform;
        }

        double pow = 1.0;
        double current = x;

        while (binaryform > 0) {
            if ((binaryform & 1L) == 1L) {
                pow *= current;
            }
            current *= current;
            binaryform >>= 1;
        }

        return isNegative ? 1.0 / pow : pow;
    }
}