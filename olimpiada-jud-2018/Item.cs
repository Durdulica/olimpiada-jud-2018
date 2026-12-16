using System.Windows.Forms;

namespace olimpiada_jud_2018
{
    public class Item
    {
        public int IdItem { get; set; }
        public int TipItem { get; set; }
        public string EnuntItem { get; set; }
        public string RaspunsItem { get; set; }
        public string Raspuns2Item { get; set; }
        public string Raspuns3Item { get; set; }
        public string Raspuns4Item { get; set; }
        public string RaspunsCorectItem {  get; set; }

        public Item(int idItem, int tipItem, string enuntItem, string raspunsItem, string raspun2Item, 
            string raspun3Item, string raspun4Item, string raspunsCorectItem)
        {
            IdItem = idItem;
            TipItem = tipItem;
            EnuntItem = enuntItem;
            RaspunsItem = raspunsItem;
            Raspuns2Item = raspun2Item;
            Raspuns3Item = raspun3Item;
            Raspuns4Item = raspun4Item;
            RaspunsCorectItem = raspunsCorectItem;
        }
    }
}
