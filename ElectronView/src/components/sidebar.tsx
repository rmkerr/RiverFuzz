import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import {  Menu } from 'antd';
import { AimOutlined, DeploymentUnitOutlined } from '@ant-design/icons';

import styles from './Sidebar.module.css'

const items = [
    {
      label: (
        <Link to="/"></Link>
      ),
      icon: <AimOutlined style={{ fontSize: '32px' }} />,
      key: 'hello1',
    },
    {
      label: (
        <Link to="/hello"></Link>
      ),
      icon: <DeploymentUnitOutlined style={{ fontSize: '32px' }} />,
      key: 'hello2',
    },
  ];

export default function Sidebar() {
    const [current, setCurrent] = useState('mail');
    return (
        <Menu selectedKeys={[current]} mode="inline" theme='dark' items={items} />
    );
}