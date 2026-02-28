import React from 'react';
import styles from './Card.module.css';

export function Card({
    children,
    title,
    subtitle,
    icon,
    actions,
    onClick,
    className = '',
    variant = 'default' // default, highlighted, bordered
}) {
    return (
        <div
            className={`${styles.card} ${styles[variant]} ${onClick ? styles.clickable : ''} ${className}`}
            onClick={onClick}
        >
            {(title || icon) && (
                <div className={styles.header}>
                    {icon && <div className={styles.icon}>{icon}</div>}
                    <div className={styles.headerText}>
                        {title && <h3 className={styles.title}>{title}</h3>}
                        {subtitle && <p className={styles.subtitle}>{subtitle}</p>}
                    </div>
                    {actions && <div className={styles.actions}>{actions}</div>}
                </div>
            )}
            <div className={styles.content}>
                {children}
            </div>
        </div>
    );
}
