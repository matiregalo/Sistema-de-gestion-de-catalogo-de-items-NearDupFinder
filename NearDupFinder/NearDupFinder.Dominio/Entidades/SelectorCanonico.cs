namespace NearDupFinder.Dominio.Entidades;

public class SelectorCanonico
{
    public static Item SeleccionarCanonico(List<Item> items)
    {
        if (items == null || items.Count == 0)
            throw new ArgumentException("La lista de items no puede estar vacía");
    
        if (items.Count == 1)
            return items[0];
    
        Item canonico = items[0];
    
        foreach (var item in items.Skip(1))
        {
            if (item.Descripcion.Length > canonico.Descripcion.Length)
            {
                canonico = item;
            }
            else if (item.Descripcion.Length == canonico.Descripcion.Length)
            {
                if (item.Titulo.Length > canonico.Titulo.Length)
                {
                    canonico = item;
                }
            }
        }
    
        return canonico;
    }

}