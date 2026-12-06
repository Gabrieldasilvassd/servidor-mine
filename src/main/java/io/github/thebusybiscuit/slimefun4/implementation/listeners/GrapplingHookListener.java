package io.github.thebusybiscuit.slimefun4.implementation.listeners;

import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.ConcurrentHashMap;

import javax.annotation.Nonnull;
import javax.annotation.Nullable;
import javax.annotation.ParametersAreNonnullByDefault;

import org.bukkit.Location;
import org.bukkit.entity.Arrow;
import org.bukkit.entity.Bat;
import org.bukkit.entity.Player;
import org.bukkit.event.EventHandler;
import org.bukkit.event.Listener;
import org.bukkit.event.entity.EntityDamageByEntityEvent;
import org.bukkit.event.entity.EntityDamageEvent;
import org.bukkit.event.entity.EntityDamageEvent.DamageCause;
import org.bukkit.event.entity.EntityPortalEnterEvent;
import org.bukkit.event.entity.PlayerLeashEntityEvent;
import org.bukkit.event.entity.ProjectileHitEvent;
import org.bukkit.event.hanging.HangingBreakByEntityEvent;
import org.bukkit.event.player.PlayerKickEvent;
import org.bukkit.event.player.PlayerQuitEvent;
import org.bukkit.inventory.ItemStack;
import org.bukkit.util.Vector;

import io.github.thebusybiscuit.slimefun4.api.items.SlimefunItem;
import io.github.thebusybiscuit.slimefun4.implementation.Slimefun;
import io.github.thebusybiscuit.slimefun4.implementation.items.tools.GrapplingHook;

/**
 * This {@link Listener} is responsible for the mechanics behind the {@link GrapplingHook}.
 * 
 * @author TheBusyBiscuit
 * @author Linox
 * @author BlackBeltPanda
 * 
 * @see GrapplingHook
 *
 */
public class GrapplingHookListener implements Listener {

    private GrapplingHook grapplingHook;

    // Folia: changed from several region threads at once
    private final Map<UUID, GrapplingHookEntity> activeHooks = new ConcurrentHashMap<>();
    private final Set<UUID> invulnerability = ConcurrentHashMap.newKeySet();

    public void register(@Nonnull Slimefun plugin, @Nonnull GrapplingHook grapplingHook) {
        plugin.getServer().getPluginManager().registerEvents(this, plugin);

        this.grapplingHook = grapplingHook;
    }

    @EventHandler
    public void onArrowHitEntity(EntityDamageByEntityEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        if (e.getDamager() instanceof Arrow arrow) {
            handleGrapplingHook(arrow);
        }
    }

    @EventHandler
    public void onArrowHitSurface(ProjectileHitEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        Slimefun.runSync(e.getEntity().getLocation(), () -> {
            if (e.getEntity() instanceof Arrow arrow) {
                handleGrapplingHook(arrow);
            }
        }, 2L);
    }

    @EventHandler
    public void onArrowHitHanging(HangingBreakByEntityEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        // This is called when the arrow shoots off a painting or an item frame
        if (e.getRemover() instanceof Arrow arrow) {
            handleGrapplingHook(arrow);
        }
    }

    @EventHandler
    public void onLeave(PlayerQuitEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        UUID uuid = e.getPlayer().getUniqueId();
        activeHooks.remove(uuid);
        invulnerability.remove(uuid);
    }

    @EventHandler
    public void onLeave(PlayerKickEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        UUID uuid = e.getPlayer().getUniqueId();
        activeHooks.remove(uuid);
        invulnerability.remove(uuid);
    }

    @EventHandler
    public void onFallDamage(EntityDamageEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        if (e.getEntity() instanceof Player && e.getCause() == DamageCause.FALL && invulnerability.remove(e.getEntity().getUniqueId())) {
            e.setCancelled(true);
        }
    }

    @EventHandler
    public void onPortalEnter(EntityPortalEnterEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        if (e.getEntity() instanceof Arrow arrow) {
            handleGrapplingHook(arrow);
        }
    }

    // Fixing Issue #2351
    @EventHandler
    public void onLeash(PlayerLeashEntityEvent e) {
        if (grapplingHook.isDisabled()) {
            return;
        }

        Player p = e.getPlayer();

        ItemStack item = p.getInventory().getItemInMainHand();
        SlimefunItem slimeItem = SlimefunItem.getByItem(item);

        if (slimeItem instanceof GrapplingHook) {
            e.setCancelled(true);
        }
    }

    private void handleGrapplingHook(@Nullable Arrow arrow) {
        if (arrow != null && arrow.isValid() && arrow.getShooter() instanceof Player player) {
            GrapplingHookEntity hook = activeHooks.get(player.getUniqueId());

            if (hook != null) {
                Location target = arrow.getLocation();
                hook.drop(target);
                hook.remove();

                // Folia: this runs on the arrow's region, the player can be in another one
                // (long grapple), so the pull runs on the player's own thread.
                Slimefun.runSync(player, () -> pull(player, target));
                Slimefun.runSync(() -> activeHooks.remove(player.getUniqueId()), 20L);
            }
        }
    }

    @ParametersAreNonnullByDefault
    private void pull(Player player, Location target) {
        if (!player.isValid() || !player.getWorld().equals(target.getWorld())) {
            return;
        }

        if (player.getLocation().distance(target) < 3.0) {
            Vector velocity = new Vector(0.0, 0.2, 0.0);

            if (target.getY() <= player.getLocation().getY()) {
                velocity = target.toVector().subtract(player.getLocation().toVector());
            }

            player.setVelocity(velocity);
            return;
        }

        Location l = player.getLocation();
        l.setY(l.getY() + 0.5);

        double g = -0.08;
        double d = target.distance(l);
        double t = d;
        double vX = (1.0 + 0.08 * t) * (target.getX() - l.getX()) / t;
        double vY = (1.0 + 0.04 * t) * (target.getY() - l.getY()) / t - 0.5D * g * t;
        double vZ = (1.0 + 0.08 * t) * (target.getZ() - l.getZ()) / t;

        Vector velocity = player.getVelocity();
        velocity.setX(vX);
        velocity.setY(vY);
        velocity.setZ(vZ);

        // Folia has no synchronous teleport: lift the player first, then apply the pull
        // (a teleport would reset the velocity), back on the player's thread.
        player.teleportAsync(l).thenRun(() -> Slimefun.runSync(player, () -> player.setVelocity(velocity)));
    }

    public boolean isGrappling(@Nonnull UUID uuid) {
        return activeHooks.containsKey(uuid);
    }

    @ParametersAreNonnullByDefault
    public void addGrapplingHook(Player p, Arrow arrow, Bat bat, boolean dropItem, long despawnTicks, boolean wasConsumed) {
        GrapplingHookEntity hook = new GrapplingHookEntity(p, arrow, bat, dropItem, wasConsumed);
        UUID uuid = p.getUniqueId();

        activeHooks.put(uuid, hook);

        // To fix issue #253
        Slimefun.runSync(p, () -> {
            GrapplingHookEntity entity = activeHooks.get(uuid);

            if (entity != null) {
                Slimefun.getBowListener().getProjectileData().remove(uuid);
                entity.remove();

                Slimefun.runSync(p, () -> {
                    activeHooks.remove(uuid);
                    invulnerability.remove(uuid);
                }, 20L);
            }
        }, despawnTicks);
    }
}
