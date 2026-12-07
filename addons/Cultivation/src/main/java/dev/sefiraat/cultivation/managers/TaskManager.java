package dev.sefiraat.cultivation.managers;

import com.google.common.base.Preconditions;
import dev.sefiraat.cultivation.Cultivation;
import dev.sefiraat.cultivation.implementation.listeners.OrphanDisplayListener;
import org.bukkit.Bukkit;

/**
 * This class is used to run Runnables from one place
 */
public class TaskManager {

    private static TaskManager instance;

    public TaskManager() {
        Preconditions.checkArgument(instance == null, "Cannot create a new instance of the TaskManager");
        instance = this;
        Cultivation plugin = Cultivation.getInstance();
        // servidor-mine (Folia): sem varredura de todos os mundos ao ligar (o Folia nao deixa uma thread ler as
        // entidades de todas as regioes, e nao ha chunks de spawn carregados antes dos plugins). Cada chunk que
        // carrega dispara EntitiesLoadEvent e o OrphanDisplayListener limpa ali, na regiao certa.
    }

    public static TaskManager getInstance() {
        return instance;
    }
}
