import React from 'react';
import styles from './ErrorMessage.module.css';

export function ErrorMessage({
    title = 'Errore',
    message,
    onRetry,
    showRetry = true
}) {
    return (
        <div className={styles.errorContainer}>
            <div className={styles.iconContainer}>
                <svg className={styles.icon} fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2}
                          d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
            </div>
            <h3 className={styles.title}>{title}</h3>
            <p className={styles.message}>{message || 'Si è verificato un errore. Riprova più tardi.'}</p>
            {showRetry && onRetry && (
                <button onClick={onRetry} className={styles.retryButton}>
                    Riprova
                </button>
            )}
        </div>
    );
}
