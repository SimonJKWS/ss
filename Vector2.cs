namespace ssbot_6_cs {
    internal struct Vector2 {
        public float x;
        public float y;

        public Vector2(float x, float y) {
            this.x = x;
            this.y = y;
        }

        public static Vector2 zero => new Vector2(0, 0);

        public static Vector2 operator +(Vector2 a, Vector2 b) {
            return new Vector2(a.x + b.x, a.y + b.y);
        }

        public static Vector2 operator -(Vector2 a, Vector2 b) {
            return new Vector2(a.x - b.x, a.y - b.y);
        }

        public static Vector2 operator *(Vector2 a, float b) {
            return new Vector2(a.x * b, a.y * b);
        }

        public static Vector2 operator /(Vector2 a, float b) {
            return new Vector2(a.x / b, a.y / b);
        }

        public static Vector2 operator *(float b, Vector2 a) {
            return new Vector2(a.x * b, a.y * b);
        }

        public static Vector2 operator /(float b, Vector2 a) {
            return new Vector2(a.x / b, a.y / b);
        }

        public static Vector2 operator -(Vector2 a) {
            return new Vector2(-a.x, -a.y);
        }

        public static bool operator ==(Vector2 a, Vector2 b) {
            return a.x == b.x && a.y == b.y;
        }

        public static bool operator !=(Vector2 a, Vector2 b) {
            return a.x != b.x || a.y != b.y;
        }

        public override bool Equals(object? obj) {
            if(obj is Vector2) {
                return this == (Vector2)obj;
            }
            return false;
        }

        public override int GetHashCode() {
            return base.GetHashCode();
        }

        public override string ToString() {
            return $"({x}, {y})";
        }

        public float magnitude => (float)Math.Sqrt(x * x + y * y);

        public float SqrMagnitude() {
            return x * x + y * y;
        }

        public Vector2 Normalized() {
            return this / magnitude;
        }

        public static float Dot(Vector2 a, Vector2 b) {
            return a.x * b.x + a.y * b.y;
        }

        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) {
            return a + (b - a) * t;
        }

        public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) {
            return a + (b - a) * t;
        }

        public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta) {
            Vector2 a = target - current;
            float magnitude = a.magnitude;
            if(magnitude <= maxDistanceDelta || magnitude == 0f) {
                return target;
            }
            return current + a / magnitude * maxDistanceDelta;
        }

        public static Vector2 Scale(Vector2 a, Vector2 b) {
            return new Vector2(a.x * b.x, a.y * b.y);
        }

        public Vector2 normalized {
            get {
                float magnitude = this.magnitude;
                if(magnitude > 1E-05f) {
                    return this / magnitude;
                } else {
                    return Vector2.zero;
                }
            }
        }

        public void Normalize() {
            float magnitude = this.magnitude;
            if(magnitude > 1E-05f) {
                this /= magnitude;
            } else {
                this = Vector2.zero;
            }
        }

        public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) {
            if(vector.SqrMagnitude() > maxLength * maxLength) {
                return vector.Normalized() * maxLength;
            }
            return vector;
        }

        public static float Distance(Vector2 a, Vector2 b) {
            return (a - b).magnitude;
        }

        public static float SqrDistance(Vector2 a, Vector2 b) {
            return (a - b).SqrMagnitude();
        }

        public static float Cross(Vector2 a, Vector2 b) {
            return a.x * b.y - a.y * b.x;
        }

        public static double AngleFromTo(Vector2 from, Vector2 to) {
            float xDiff = to.x - from.x;
            float yDiff = to.y - from.y;
            return Math.Atan2(yDiff, xDiff) / Math.PI;
        }
    }
}
