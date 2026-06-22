namespace Clases
{
    public class Ciudad
    {
        public string nomb;
        public string tipo_clima;
        public float temper;

        public override string ToString()
        {
            return $"{nomb} + (Clima: {tipo_clima} - {temper} C°)";
        }
    }
}