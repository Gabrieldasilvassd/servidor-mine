package com.github.drakescraft_labs.sfcalc;

import java.util.logging.Level;
import java.util.logging.Logger;

/**
 * servidor-mine: substitui o io.github.seggan.errorreporter.ErrorReporter, que enviava
 * relatórios de erro para um servidor externo. Aqui o erro só vai para o log do servidor.
 */
public final class ErrorReporter {

    private final Logger logger;

    public ErrorReporter(Logger logger) {
        this.logger = logger;
    }

    public void executeOrElseReport(Runnable runnable) {
        try {
            runnable.run();
        } catch (RuntimeException | LinkageError x) {
            logger.log(Level.SEVERE, "SFCalc error", x);
        }
    }
}
