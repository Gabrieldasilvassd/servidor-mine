package net.guizhanss.fastmachines.implementation.tasks

import net.guizhanss.fastmachines.FastMachines
import net.guizhanss.fastmachines.core.FMRegistry
import org.bukkit.Bukkit
import java.util.logging.Level

class FastMachineTickingTask {

    init {
        FMRegistry.enabledFastMachines.forEach { fm ->
            FastMachines.scheduler().repeatAsync(FastMachines.configService.fmTickRate.value) {
                for ((pos, cache) in fm.caches) {
                    // servidor-mine (Folia): o menu da maquina e lido/atualizado na regiao do bloco
                    Bukkit.getRegionScheduler().execute(FastMachines.instance, pos.world, pos.x shr 4, pos.z shr 4) {
                        try {
                            cache.tick()
                        } catch (ex: Exception) {
                            FastMachines.log(
                                Level.SEVERE,
                                ex,
                                "An error has occurred while ticking ${fm.javaClass.simpleName} at ${pos.world.name} ${pos.x} ${pos.y} ${pos.z}",
                            )
                        }
                    }
                }
            }
        }
    }
}