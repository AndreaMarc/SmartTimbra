import React from 'react';
import styles from './LoadingSpinner.module.css';

export function LoadingSpinner({ message = 'Caricamento in corso...', size = 'medium' }) {
    return (
        <div className={`${styles.loadingContainer} ${styles[size]}`}>
            <div className={styles.spinner}></div>
            {message && <p className={styles.message}>{message}</p>}
        </div>
    );
}
