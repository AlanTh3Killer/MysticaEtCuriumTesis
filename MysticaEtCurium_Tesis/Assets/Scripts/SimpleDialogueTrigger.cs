using UnityEngine;

public class SimpleDialogueTrigger : MonoBehaviour
{
    public DialogueSystem dialogue;

    private bool introShown = false;
    private bool firstInspectShown = false;
    private bool firstCorrectShown = false;

    public void PlayDialogue()
    {
        if (dialogue == null)
        {
            Debug.LogWarning("No hay DialogueSystem asignado en el trigger.");
            return;
        }

        if (!DialogueSystem.DialogoActivo)
            dialogue.IniciarDialogo();
    }

    // FIX: Solo se llama UNA VEZ al inicio
    public void IntroDialogue()
    {
        if (dialogue == null) return;
        if (introShown) return; // ← ESTO EVITA REPETICIÓN

        introShown = true;

        dialogue.IniciarDialogoConLineas(
            new string[]
            {
                "UGH! MIRA LO QUE HICISTE!!",
                "...",
                "Ah...ok ok...dejame pensar un segundo. Creo que puedo arreglarlo. Solo necesito 7 dias.",
                "EH! Pero no creas que tendras descanso durante esos 7 dias",
                "Tendras que trabajar el doble de duro para que me demuestre que siguen siendo digno de mi confianza y de ser mi aprendiz",
                "Bueno... pues este sera el primer dia de prueba. Asi que tendremos que repasar lo basico",
                "...",
                "Claramete",
                "Puedes empezar con los items del suelo",
                "Los demas iran apareciendo cuando termines con alguno de los que ya estan",
                "Una vez que tomes un item, traelo de vuelta a la mesa de inspeccion.",
                "(F cerca de mesa de inspeccion.)"
            }
        );
    }

    // FIX: Diálogo de inspección solo la primera vez
    public void NotifyInspect()
    {
        if (dialogue == null) return;
        if (firstInspectShown) return; // ← EVITA REPETICIÓN

        firstInspectShown = true;

        dialogue.IniciarDialogoConLineas(
            new string[]
            {
                "Muy bien, inspecciona, CON CUIDADO!!",
                "Tienes que identificar con las herramientas de la mesa ciertas detalles del objeto",
                "(Click Izquierdo en el centro de la mesa para colocar objeto en modo inspeccion)",
                "(Click Derecho mientras se sostiene una herramienta para usarla en el objeto a inspeccionar)",
                "(Presiona TAB y dirigete a Manual para ver los tipos de objetos y sus caracteristicas)",
                "Algunos objetos presentan caracteristicas a simple vista que no necesitan ser ",
                "identificados con herramientas. Pero aun tienes que registrar estas anomalias en tu grimorio en la seccion de observaciones.",
                "(Presiona TAB y dirigete a observaciones para registrarlo)",
                "Una vez inspeccionado, debes llevar el objeto a uno de los contenedores de allá.",
                "Colocalo en el contenedor correcto",
                "(E para tomar el objeto inspeccionado)",
                "(F para salir del modo inspeccion)"
            }
        );
    }

    public void NotifyFirstCorrect()
    {
        if (firstCorrectShown) return;
        firstCorrectShown = true;

        dialogue.IniciarDialogoConLineas(
            new string[]
            {
                "Veo que has acertado por primera vez.",
                "Bien. Sigue así.",
                "Me tome la molestia de darte un cuaderno que toma notas pos si solo cuando aciertas.",
                "...A ver si asi dejas de cometer errores.",
                "(Tab para abrir grimorio)"
            }
        );
    }

    // Estos se pueden repetir
    public void NotifyCorrect()
    {
        if (dialogue == null) return;

        dialogue.IniciarDialogoConLineas(
            new string[]
            {
                "Bien hecho.",
                "...",
                "Que? Esperabas algo mas?",
                "Solo continua así y tal vez me convescas que sigues siendo de fiar."
            }
        );
    }

    public void NotifyError()
    {
        if (dialogue == null) return;

        dialogue.IniciarDialogoConLineas(
            new string[]
            {
                "No!! Ese objeto era incorrecto!!",
                "Presta mas atencion. Antes de meter los objetos tienes que inspenccionarlos bien ",
                "Y te recuerdo que tienes que convencerme de que aun me sirves como aprendiz."
            }
        );
    }
}
