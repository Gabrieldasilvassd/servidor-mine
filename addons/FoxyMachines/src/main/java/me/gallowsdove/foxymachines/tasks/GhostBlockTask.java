package me.gallowsdove.foxymachines.tasks;

import me.gallowsdove.foxymachines.FoxyMachines;
import me.gallowsdove.foxymachines.implementation.materials.GhostBlock;
import org.bukkit.Bukkit;
import org.bukkit.entity.Entity;
import org.bukkit.entity.FallingBlock;
import org.bukkit.util.Vector;

import java.util.HashSet;
import java.util.UUID;

// servidor-mine (Folia): era BukkitRunnable; cada bloco fantasma e ajustado no scheduler da propria entidade
public class GhostBlockTask implements Runnable {
    @Override
    public void run() {
        for (UUID uuid : new HashSet<>(GhostBlock.BLOCK_CACHE)) {
            Entity entity = Bukkit.getEntity(uuid);
            if (!(entity instanceof FallingBlock b) || !GhostBlock.isGhostBlock(entity)) {
                GhostBlock.BLOCK_CACHE.remove(uuid);
                continue;
            }

            b.getScheduler().run(FoxyMachines.getInstance(), task -> {
                b.setGravity(false);
                b.setVelocity(new Vector(0, 0, 0));
                b.setTicksLived(1);
            }, null);
        }
    }
}